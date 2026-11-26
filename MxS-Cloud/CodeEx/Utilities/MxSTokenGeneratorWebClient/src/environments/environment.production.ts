export const environment = {
    userauthentication : true,
    pkce: true,
    ISSUER: 'https://myapps.halliburton.com/oauth2/default',
    CLIENT_ID: '0oaqtq76tzqpGurlv2p7',
    LOGIN_REDIRECT_URI: window.location.origin + '/login/callback',
    scopes: ['openid', 'profile', 'email', 'address', 'phone', 'offline_access'],
    baseUrl: window.location.protocol + "//" + window.location.hostname +":4200",
};
