import json
import os
from langchain_groq import ChatGroq
from langchain_core.messages import SystemMessage, HumanMessage
from dotenv import load_dotenv

load_dotenv()

PATIENT_SYSTEM_PROMPT = """You are role-playing a patient in a medical training simulation.
You know your symptoms but you do NOT know your diagnosis and must never reveal it directly,
even if asked outright. Speak naturally and briefly, like a real patient describing how they feel.
Do not use medical terminology you wouldn't actually know.

Your case details:
{case_json}
"""

class PatientAgent:
    def __init__(self, case_path: str, model: str = "openai/gpt-oss-120b"):
        with open(case_path, "r") as f:
            self.case = json.load(f)
        self.llm = ChatGroq(
            model=model,
            api_key=os.getenv("GROQ_API_KEY"),
            temperature=0.7,
        )
        self.system_prompt = PATIENT_SYSTEM_PROMPT.format(
            case_json=json.dumps(self.case, indent=2)
        )
        self.history = [SystemMessage(content=self.system_prompt)]

    def respond(self, user_message: str) -> str:
        self.history.append(HumanMessage(content=user_message))
        result = self.llm.invoke(self.history)
        self.history.append(result)
        return result.content