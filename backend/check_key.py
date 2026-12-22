import os
from dotenv import load_dotenv
from groq import Groq

load_dotenv()

key = os.getenv("GROQ_API_KEY")
print("Key loaded:", bool(key))
print("Key length:", len(key) if key else 0)
print("First 6 chars:", key[:6] if key else None)

client = Groq(api_key=key)
models = client.models.list()
for m in models.data:
    print(m.id)