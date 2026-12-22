import json
import os
from langchain_groq import ChatGroq
from langchain_core.messages import SystemMessage, HumanMessage
from dotenv import load_dotenv

load_dotenv()

DIAGNOSIS_CHECK_PROMPT = """You are evaluating a biomedical engineering student's diagnosis guess
against the correct diagnosis for a clinical case. Judge based on medical meaning, not exact wording,
spelling variants, synonyms, and reasonably close phrasing should count as correct.

Correct diagnosis: {correct}
Student's guess: {guess}

Respond in this exact format:
VERDICT: CORRECT or INCORRECT or PARTIAL
EXPLANATION: one or two sentences on why, written directly to the student.
"""


class CaseOrchestrator:
    def __init__(self, case_path: str, model: str = "openai/gpt-oss-120b"):
        with open(case_path, "r") as f:
            self.case = json.load(f)
        self.used_instruments = set()
        self.llm = ChatGroq(
            model=model,
            api_key=os.getenv("GROQ_API_KEY"),
            temperature=0.2,
        )

    def use_instrument(self, instrument: str) -> str:
        findings = self.case.get("hidden_findings", {})
        key = instrument.lower().strip()
        if key not in findings:
            available = ", ".join(findings.keys())
            return f"That instrument isn't relevant here, or isn't recognized. Try one of: {available}"

        self.used_instruments.add(key)
        finding = findings[key]
        return (
            f"[{instrument.upper()} — {finding['principle']}]\n"
            f"Reading: {finding['finding']}"
        )

    def submit_diagnosis(self, guess: str) -> str:
        prompt = DIAGNOSIS_CHECK_PROMPT.format(
            correct=self.case["diagnosis"],
            guess=guess,
        )
        result = self.llm.invoke([
            SystemMessage(content="You are a fair, precise medical case evaluator."),
            HumanMessage(content=prompt),
        ])
        instruments_used = ", ".join(self.used_instruments) or "none"
        return f"{result.content}\n\nInstruments you consulted: {instruments_used}\nActual diagnosis: {self.case['diagnosis']}"