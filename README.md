/ README.md - Setup Instructions
/*
# ChatBook Platform API

A real-time chat platform API built with .NET 8, SignalR, and Entity Framework Core.

## Features

- **User Management**: Registration, authentication, and login with JWT tokens
- **Real-time Messaging**: Private and group messaging using SignalR
- **Groups**: Create, join, and manage chat groups
- **Notifications**: In-app notifications for messages and events
- **Online Status**: Track user online/offline status
- **Message Features**: Edit, delete, read receipts, typing indicators

## Technologies Used

- .NET 8
- ASP.NET Core Web API
- SignalR for real-time communication
- Entity Framework Core
- SQL Server
- JWT Authentication
- Swagger/OpenAPI

## Setup Instructions

### Prerequisites
- .NET 8 SDK
- SQL Server (LocalDB or full instance)
- Visual Studio 2022 or VS Code

### Installation Steps

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd ChatPlatform
   ```

2. **Update Connection String**
   - Open `appsettings.json`
   - Update the `DefaultConnection` string to match your SQL Server setup

3. **Install Dependencies**
   ```bash
   dotnet restore
   ```

4. **Create Database**
   ```bash
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

5. **Run the Application**
   ```bash
   dotnet run
   ```

6. **Access Swagger UI**
   - Navigate to `https://localhost:7xxx/swagger`
   - Use the interactive API documentation

## API Endpoints

### Authentication
- `POST /api/auth/register` - User registration
- `POST /api/auth/login` - User login
- `POST /api/auth/logout` - User logout
- `GET /api/auth/me` - Get current user info

### Messages
- `POST /api/messages` - Send message
- `GET /api/messages/private/{userId}` - Get private messages
- `GET /api/messages/group/{groupId}` - Get group messages
- `PUT /api/messages/{messageId}` - Edit message
- `DELETE /api/messages/{messageId}` - Delete message
- `POST /api/messages/{messageId}/read` - Mark message as read

### Groups
- `GET /api/groups` - Get user's groups
- `POST /api/groups` - Create group
- `GET /api/groups/{groupId}` - Get group details
- `PUT /api/groups/{groupId}` - Update group
- `DELETE /api/groups/{groupId}` - Delete group
- `POST /api/groups/{groupId}/members` - Add member
- `DELETE /api/groups/{groupId}/members/{memberId}` - Remove member

### Notifications
- `GET /api/notifications` - Get notifications
- `PUT /api/notifications/{id}/read` - Mark notification as read
- `PUT /api/notifications/read-all` - Mark all as read

### Users
- `GET /api/users/online` - Get online users
- `GET /api/users/search` - Search users
- `GET /api/users/{userId}` - Get user details

## SignalR Hub

Connect to `/chatHub` with authentication token in query string:
```
wss://localhost:7xxx/chatHub?access_token=your_jwt_token
```

### Hub Methods
- `SendPrivateMessage(receiverId, content, type, attachmentUrl)`
- `SendGroupMessage(groupId, content, type, attachmentUrl)`
- `JoinGroup(groupId)`
- `LeaveGroup(groupId)`
- `MarkMessageAsRead(messageId)`
- `StartTyping(receiverId, groupId)`
- `StopTyping(receiverId, groupId)`

### Hub Events (Client receives)
- `ReceivePrivateMessage(message)`
- `ReceiveGroupMessage(message)`
- `MessageSent(message)`
- `MessageRead(messageId, userId)`
- `UserStatusChanged(userId, isOnline)`
- `UserTyping(userId, userName, isTyping)`
- `UserTypingInGroup(groupId, userId, userName, isTyping)`
- `JoinedGroup(groupId)`
- `LeftGroup(groupId)`
- `Error(message)`

## Database Schema

The application uses Entity Framework Code First approach with the following main entities:

- **ApplicationUser**: Extended Identity user with additional properties
- **Group**: Chat groups with members and messages
- **GroupMember**: Junction table for group memberships with roles
- **Message**: Chat messages (private and group)
- **MessageRead**: Message read receipts
- **Notification**: User notifications

## Authentication

The API uses JWT Bearer tokens for authentication. Include the token in the Authorization header:
```
Authorization: Bearer your_jwt_token_here
```

For SignalR connections, pass the token as a query parameter:
```
?access_token=your_jwt_token_here
```

## Frontend Integration

Example JavaScript SignalR client connection:
```javascript
const connection = new signalR.HubConnectionBuilder()
    .withUrl("/chatHub", {
        accessTokenFactory: () => localStorage.getItem("token")
    })
    .build();

// Start connection
await connection.start();

// Listen for messages
connection.on("ReceivePrivateMessage", (message) => {
    console.log("New message:", message);
});

// Send message
await connection.invoke("SendPrivateMessage", receiverId, content);
```

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests if applicable
5. Submit a pull request

## License

This project is licensed under the MIT License.
*/