# ATM Web

Vue 3 + TypeScript + Vuetify front end for [atm_api](../atm_api).

## Requirements

- Node.js 20.19+

## Run

1. Create your env file, install and start the web app:

   ```bash
   cp .env.example .env
   npm install
   npm run dev
   ```

2. Open http://localhost:5173

## Environment

| Variable            | Default                  | Description         |
| ------------------- | ------------------------ | ------------------- |
| `VITE_API_BASE_URL` | `https://localhost:7123` | Base URL of atm_api |
