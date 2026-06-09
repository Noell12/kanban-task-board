# Kanban Task Board - Full Stack Challenge
Este projeto é uma aplicação full stack de um quadro Kanban simples, desenvolvido como resposta a um desafio técnico.

Permite criar, mover, listar e eliminar cartões organizados em três colunas:
- A Fazer
- Em Curso
- Concluído

## Tecnologias
Backend:
- ASP.NET Core (C#)
- REST API
- Authentication (Basic Auth)

Frontend:
- React (Vite)
- JavaScript
- Fetch API
- CSS Flexbox

## Arquitetura
O sistema está dividido em duas partes independentes:

Frontend (React):
- Responsável pela UI
- Comunicação com API via HTTP
- Gestão de estado local (useState/useEffect)

Backend (ASP.NET Core):
- Exposição de endpoints REST
- Lógica de negócio (CRUD de cards)
- Autenticação básica (Basic Auth)
- Persistência em memória

## Funcionalidades
- Criar cartões
- Listar cartões por coluna
- Mover cartões entre colunas
- Eliminar cartões
- Filtrar cartões por estado (frontend)
- API protegida com Basic Authentication

## API Endpoints
GET    /api/cards
POST   /api/cards
PATCH  /api/cards/{id}/move
DELETE /api/cards/{id}

## Autenticação
A API está protegida com Basic Authentication.

Credenciais:
- Username: admin
- Password: 1234

Todas as requests devem incluir o header:

Authorization: Basic base64(username:password)

## Como correr o projeto
### Backend
1. Abrir solução no Visual Studio
2. Correr projeto ASP.NET Core
3. API disponível em:
   https://localhost:7128

### Frontend
1. npm install
2. npm run dev
3. Abrir:
   http://localhost:5173

## Decisões técnicas
- Uso de ASP.NET Core para API por ser framework robusto e padrão no ecossistema .NET
- Uso de React para UI pela sua simplicidade e reatividade
- Persistência em memória para simplificar o desafio
- Separação em componentes (Card, Column) para melhor organização
- Re-fetch após operações para garantir consistência de dados

## Melhorias futuras
- Persistência com base de dados (SQL Server / PostgreSQL)
- Drag & Drop de cartões
- Login real com JWT
- Estados globais (Redux ou Context API)
- Testes automatizados

## Uso de IA
Utilizei ferramentas de IA como apoio durante o desenvolvimento para esclarecimento de dúvidas e aceleração de implementação, sempre com validação e compreensão do código produzido.