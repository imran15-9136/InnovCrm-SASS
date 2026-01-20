import { Environment } from '@abp/ng.core';

const baseUrl = 'http://localhost:4200';

const oAuthConfig = {
  issuer: 'https://localhost:44313/',
  redirectUri: baseUrl,
  clientId: 'InnovCrm_App',
  responseType: 'code',
  scope: 'offline_access InnovCrm',
  requireHttps: true,
};

export const environment = {
  production: true,
  application: {
    baseUrl,
    name: 'InnovCrm',
  },
  oAuthConfig,
  apis: {
    default: {
      url: 'https://localhost:44313',
      rootNamespace: 'InnovCrm',
    },
    AbpAccountPublic: {
      url: oAuthConfig.issuer,
      rootNamespace: 'AbpAccountPublic',
    },
  },
  remoteEnv: {
    url: '/getEnvConfig',
    mergeStrategy: 'deepmerge'
  }
} as Environment;
