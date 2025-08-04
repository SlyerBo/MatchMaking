# MatchMaking (Test Task)

## 📝 Description
A solution for grouping players into matches. The system consists of two services:
1. **MatchMaking.Service** — HTTP API for matchmaking requests and match retrieval.
2. **MatchMaking.Worker** — background workers that group players into matches using Kafka.

## 🛠 Tech Stack
- .NET 9
- Kafka (Bitnami)
- Redis (reserved for future use)
- Docker Compose

## 📦 Project Structure
```
/docker-compose.yml
/MatchMaking.Service
  /Controllers
  /Services
/MatchMaking.Worker
```

## 🚀 How to Run the Project

1. **Build and launch the infrastructure using Docker Compose:**
   ```bash
   docker-compose up --build
   ```

2. Wait until all services are up:
   - Kafka available at: `localhost:9092`
   - API available at: `http://localhost:5000`

## 📡 API Endpoints

### 1. Match Search
**POST** `/matchmaking/search?userId={userId}`

- Query Parameter:
  - `userId` (string) — User Identifier
- Response: `204 No Content`
- Rate Limit: max 1 request per 100 ms per user (client-side or API Gateway enforced)

### 2. Retrieve Match Information
**GET** `/matchmaking/info?userId={userId}`

- Query Parameter:
  - `userId` (string)
- Responses:
  - `200 OK` + JSON:
    ```json
    {
      "matchId": "uuid-here",
      "userIds": ["user1", "user2", "user3"]
    }
    ```
  - `404 Not Found` — if no match is found yet

## 🧩 How It Works
1. The client calls **/search** — a matchmaking request is sent to Kafka topic `matchmaking.request`.
2. **MatchMaking.Worker** listens to requests and accumulates players into groups of 3.
3. Once enough players are collected, it generates a match and sends it to Kafka topic `matchmaking.complete`.
4. **MatchMaking.Service** listens to this topic and stores the match information.
5. The client polls **/info** to retrieve their current match status.

## ⚙️ Infrastructure Components
- **Kafka + Zookeeper** — message broker
- **Redis** — reserved for match storage (currently in-memory)
- **MatchMaking.Service** — API service
- **MatchMaking.Worker** — background processing (2 instances)

## 💡 Possible Improvements (Optional)
- Use Redis for persistent match storage.
- Implement API Gateway level rate limiting.
- Add unit and integration tests.
- Docker healthchecks for all services.

## 🧑‍💻 Running Locally Without Docker
1. Launch Kafka and Redis manually on your machine.
2. Run MatchMaking.Service and MatchMaking.Worker using your IDE.
3. Set Kafka and Redis connection strings via configuration.
