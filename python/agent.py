import json
import os
import sys
from anthropic import Anthropic

#function list_files
def list_files(path):
    if(not os.path.exists(path)): return f"Папка не найдена: {path}"

    temp_list = []

    lists = os.listdir(path)   

    for file in lists: 
        if(os.path.isfile(os.path.join(path, file))): temp_list.append(file)
     
    if(not temp_list ): return f"Папка пустая {path}"    
    return f"В папке {path} такие файлы {",".join(temp_list)}"

#call list_files   
print(list_files("."))
print(list_files("C:\\nope"))
print(list_files("empty"))

#disc of tool like visit card
list_files_tool = {
    "name": "list_files",
    "description": "Lists the files in a directory on the local machine. Returns only file names (not their contents), separated by commas. Does not include subdirectories. Use this when the user asks what files are in a folder.",
    "input_schema": {
        "type": "object",
        "properties": {
            "path": {
                "type": "string",
                "description": "Absolute or relative path to the directory, for example \"C:\\Projects\" or \".\"."
            }
        },
        "required": ["path"]
    }
}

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

