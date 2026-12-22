from agents.patient_agent import PatientAgent
from agents.orchestrator import CaseOrchestrator

def main():
    case_path = "cases/case_001.json"
    patient = PatientAgent(case_path=case_path)
    case = CaseOrchestrator(case_path=case_path)

    print("Patient simulation started.")
    print("Commands: talk normally to the patient, 'use <instrument>' to get a reading, 'diagnose <your guess>' to submit, 'quit' to exit.\n")

    while True:
        user_input = input("You: ").strip()
        if user_input.lower() in ("quit", "exit"):
            break
        elif user_input.lower().startswith("use "):
            instrument = user_input[4:]
            print(case.use_instrument(instrument), "\n")
        elif user_input.lower().startswith("diagnose ") or user_input.lower().startswith("diagnosis "):
            guess = user_input[9:]
            print(case.submit_diagnosis(guess), "\n")
            break
        else:
            response = patient.respond(user_input)
            print(f"Patient: {response}\n")

if __name__ == "__main__":
    main()