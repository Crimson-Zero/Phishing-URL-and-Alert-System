import requests
import time

from credentials import *

URLSCANKEY = URLSCANAPIKEY


post_url = "https://urlscan.io/api/v1/scan"

payload = {
  "url": "192.com/atoz/people/oakley/patrick/",
  "visibility": "public",
}

headers = {
  "Content-Type": "application/json",
  "api-key": URLSCANKEY
}

submission_response = requests.post(post_url, json=payload, headers=headers)

data = submission_response.json()

print(data)

Submission_UUID = data['uuid']
print(Submission_UUID)

time.sleep(300)

submission_url = "https://urlscan.io/api/v1/result/" + Submission_UUID + "/"

scan_response = requests.get(submission_url, headers=headers)

scan_results = scan_response.json()

print(scan_results)






