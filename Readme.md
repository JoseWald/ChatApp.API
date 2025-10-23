#Lancer le projt :
dotnet build
dotnet run

#Get all user:
curl -X GET https://didactic-palm-tree-9774r5jgg4vj27g7g-5001.app.github.dev/users

#Get all online user:
curl -X GET https://didactic-palm-tree-9774r5jgg4vj27g7g-5001.app.github.dev/users/online


#Login
curl -X POST https://didactic-palm-tree-9774r5jgg4vj27g7g-5001.app.github.dev/login \
-H "Content-Type: application/json" \
-d '{
  "username": "Alice",
  "passwordHash": "hashed-password-1"
}'


#Logout
curl -X POST https://didactic-palm-tree-9774r5jgg4vj27g7g-5001.app.github.dev/logout \
-H "Content-Type: application/json" \
-d '{
  "username": "Alice",
  "passwordHash": "hashed-password-1"
}'

