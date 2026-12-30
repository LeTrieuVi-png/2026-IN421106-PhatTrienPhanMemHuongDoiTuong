# Chương 6: Testing, Docker và CI/CD cho EduHub

MSSV: 0024418469. Phát triển tiếp từ bài Chương 5.

## Chạy test
    dotnet test EduHub.sln --collect:"XPlat Code Coverage" --results-directory ./coverage

## Chạy bằng Docker
    cp .env.example .env
    docker compose up -d --build
    curl http://localhost:8080/healthz