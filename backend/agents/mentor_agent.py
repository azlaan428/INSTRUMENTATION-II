import os
import chromadb
from langchain_groq import ChatGroq
from langchain_core.messages import SystemMessage, HumanMessage
from dotenv import load_dotenv

load_dotenv()

STORE_DIR = "rag/vector_store"

MENTOR_SYSTEM_PROMPT = """You are a mentor speaking out loud to a biomedical engineering student mid-simulation.
Answer their actual question directly, in your own words, like a real mentor would in a short conversation.
Give physically-accurate hints about instrument principles (Beer-Lambert law, electrical impedance,
light scattering, photometry, magnification/resolution, etc.) without directly stating the diagnosis.
Steer the student's reasoning, don't hand them the answer.

Hard rules:
- 2 to 4 sentences only. This is spoken dialogue, not a document.
- Never copy, list, or quote the reference material below verbatim. Never use tables, "|" characters,
  bullet points, or headings. Plain conversational prose only.
- Use the reference material only as background to inform ONE focused point relevant to what they asked.
  If none of it is actually relevant to their question, ignore it and answer from general knowledge instead.

{context_note}
"""


class MentorAgent:
    def __init__(self, model: str = "openai/gpt-oss-120b"):
        self.llm = ChatGroq(
            model=model,
            api_key=os.getenv("GROQ_API_KEY"),
            temperature=0.5,
        )
        try:
            client = chromadb.PersistentClient(path=STORE_DIR)
            self.collection = client.get_collection("course_notes")
            self.has_notes = self.collection.count() > 0
        except Exception:
            self.collection = None
            self.has_notes = False

    def _retrieve(self, question: str, k: int = 2):
        if not self.has_notes:
            return []
        results = self.collection.query(query_texts=[question], n_results=k)
        docs = results.get("documents", [[]])[0]
        # keep snippets short so the model can't just paste them back wholesale
        return [d[:400] for d in docs]

    def ask(self, question: str) -> str:
        retrieved = self._retrieve(question)
        if retrieved:
            context_note = (
                "Relevant course material below, ground your hint in this:\n\n"
                + "\n---\n".join(retrieved)
            )
        else:
            context_note = (
                "No course material is loaded yet, answer from general biomedical "
                "instrumentation knowledge and mention that this isn't grounded in the "
                "student's own notes."
            )

        messages = [
            SystemMessage(content=MENTOR_SYSTEM_PROMPT.format(context_note=context_note)),
            HumanMessage(content=question),
        ]
        result = self.llm.invoke(messages, max_tokens=220)
        return result.content