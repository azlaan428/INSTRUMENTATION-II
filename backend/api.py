from fastapi import FastAPI
from fastapi.middleware.cors import CORSMiddleware
from pydantic import BaseModel
from agents.patient_agent import PatientAgent
from agents.mentor_agent import MentorAgent
from agents.orchestrator import CaseOrchestrator

app = FastAPI()

# Allow the SIM-IE web app (and any local dev server) to call this backend
# from inside its embedded iframe. Different port = different origin to the
# browser, so this is needed even when everything runs on localhost.
app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"],
    allow_methods=["*"],
    allow_headers=["*"],
)

# single active session for now, fine for a solo demo, multi-session comes later if needed
session = {"patient": None, "orchestrator": None}
mentor = MentorAgent()


class StartCaseRequest(BaseModel):
    case_path: str


class MessageRequest(BaseModel):
    message: str


class InstrumentRequest(BaseModel):
    instrument: str


class DiagnosisRequest(BaseModel):
    guess: str


class MentorRequest(BaseModel):
    question: str


@app.post("/start_case")
def start_case(req: StartCaseRequest):
    session["patient"] = PatientAgent(case_path=req.case_path)
    session["orchestrator"] = CaseOrchestrator(case_path=req.case_path)
    return {"status": "ok", "case_path": req.case_path}


@app.post("/patient/message")
def patient_message(req: MessageRequest):
    if session["patient"] is None:
        return {"error": "No case started. Call /start_case first."}
    return {"response": session["patient"].respond(req.message)}


@app.post("/instrument/use")
def use_instrument(req: InstrumentRequest):
    if session["orchestrator"] is None:
        return {"error": "No case started. Call /start_case first."}
    return {"result": session["orchestrator"].use_instrument(req.instrument)}


@app.post("/diagnosis/submit")
def submit_diagnosis(req: DiagnosisRequest):
    if session["orchestrator"] is None:
        return {"error": "No case started. Call /start_case first."}
    return {"result": session["orchestrator"].submit_diagnosis(req.guess)}


@app.post("/mentor/ask")
def mentor_ask(req: MentorRequest):
    return {"result": mentor.ask(req.question)}