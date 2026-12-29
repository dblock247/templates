//
import { env } from 'node:process';

const target = env.ASPNETCORE_HTTPS_PORT
  ? `https://localhost:${env.ASPNETCORE_HTTPS_PORT}`
  : env.ASPNETCORE_URLS
    ? env.ASPNETCORE_URLS.split(';')[0]
    : 'https://localhost:4200';

const PROXY_CONFIG = [
  {
    context: [
      // from old app
      "/api",
      "/backend",
      "/swagger",
      "/connect",
      "/oauth",
      "/.well-known",
      "/login",

      // BFF Management Routes
      "/bff",
      "/weeklypicks",
      // OIDC Handler Routes
      "/signin-oidc",
      "/signout-callback-oidc",

      // API Routes
      "/todos",
    ],
    target,
    secure: false,
    // changeOrigin: true // Recommended for Vite to avoid host-header mismatches
  }
];

export default PROXY_CONFIG;
