import json
import os
import sys
from anthropic import Anthropic

api_key = os.environ.get("ANTHROPIC_API_KEY")
if not api_key:
    print("Key not found.")
    sys.exit(1)
print("Ключ найден")

client = Anthropic(api_key = api_key)

response = client.messages.create(
    model="claude-haiku-5-5",
    max_tokens= 1024,
    messages=[{"role": "user", "content": "Сколько будет 2+2?"}])

print(f"Reason: {response.stop_reason}")
for block in response.content:
    if (block.type == "text"):
        print(block.text)    
print(f"Inputtokens: {response.usage.input_tokens}")   
print(f"Out_tokens: {response.usage.output_tokens}")  