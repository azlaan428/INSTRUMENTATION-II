from agents.mentor_agent import MentorAgent

mentor = MentorAgent()
print("Has notes loaded:", mentor.has_notes)
print(mentor.ask("I think the patient's red blood cells look smaller than normal under the microscope, what could that mean?"))