#!/bin/bash
openapi-generator generate -i http://localhost:5000/swagger/v1/swagger.json -g csharp -o sdk/csharp