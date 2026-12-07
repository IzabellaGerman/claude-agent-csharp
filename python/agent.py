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
# print(list_files("."))
# print(list_files("C:\\nope"))
# print(list_files("empty"))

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

#checking key
api_key = os.environ.get("ANTHROPIC_API_KEY")
if not api_key:
    print("Key not found.")
    sys.exit(1)
print("Ключ найден")

#create client
client = Anthropic(api_key = api_key)

#call model
question = input("Вопрос: ")

messages = [{"role": "user", "content": question}]

for i in range(10):
    print(f"--- Step {i + 1}")
    response = client.messages.create(
        model ="claude-haiku-5-5",
        max_tokens= 1024,
        messages = messages,
        tools = [list_files_tool])

    messages.append({"role": "assistant", "content": response.content})

    if  response.stop_reason != "tool_use": 
        for block in response.content:
              if block.type == "text":
                    print(block.text)
        break
    
    tool_results = []

    #print result
    print(f"Reason: {response.stop_reason}")
    for block in response.content:
        if (block.type == "text"):
            print(block.text)  
        if (block.type == "tool_use"):
            result = list_files(block.input["path"])         
            print(result)    
            tool_results.append({
                "type": "tool_result",
                "tool_use_id": block.id,
                "content": result
            }) 
    messages.append({"role": "user", "content": tool_results})       

                       
print(f"Inputtokens: {response.usage.input_tokens}")   
print(f"Out_tokens: {response.usage.output_tokens}") 


