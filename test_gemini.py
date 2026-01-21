import requests
import json

url = "https://generativelanguage.googleapis.com/v1beta/models/gemini-flash-latest:generateContent?key=AIzaSyBucbzrqCEwuoR24_vJalr0l_dmDsKohVI"

payload = {
    "contents": [{
        "parts": [{
            "text": "Hello"
        }]
    }]
}

headers = {
    "Content-Type": "application/json"
}

try:
    response = requests.post(url, headers=headers, data=json.dumps(payload))
    print(f"Status Code: {response.status_code}")
    print(f"Response: {response.text}")
except Exception as e:
    print(f"Error: {e}")
