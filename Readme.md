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

#Envoyer message:
curl -X POST https://didactic-palm-tree-9774r5jgg4vj27g7g-5001.app.github.dev/messages \
-H "Content-Type: application/json" \
-d '{
  "senderId": "fafc2303-efa6-4e83-ae88-983d00e2de01",
  "receiverId": "c8097988-7c17-45ab-8bf9-b44a5a0c7d5e",
  "content": "SalutBob"
}'




#Liste des messages:
curl -X GET https://didactic-palm-tree-9774r5jgg4vj27g7g-5001.app.github.dev/messages


#Liste d'un message reçu par un user:
curl -X GET https://didactic-palm-tree-9774r5jgg4vj27g7g-5001.app.github.dev/messages/received/c8097988-7c17-45ab-8bf9-b44a5a0c7d5e

#Transerer de fichier:

#Fichier recu:

#Fichier recu par un user:

