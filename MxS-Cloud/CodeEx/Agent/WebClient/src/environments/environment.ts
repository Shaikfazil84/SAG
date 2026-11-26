export const environment = {
    userauthentication: true,
    pkce: true,
    stageISSUER: 'https://myappstest.halliburton.com/oauth2/default',
    stageCLIENT_ID: '0oa1lkvhinueYqcQm0h8',

    localISSUER: 'https://myappstest.halliburton.com/oauth2/default',
    localCLIENT_ID: '0oa1lkvhinueYqcQm0h8',
    
    prodISSUER: 'https://myapps.halliburton.com/oauth2/default',
    prodCLIENT_ID: '0oaqtq76tzqpGurlv2p7',
    prodScopes: ['openid', 'profile', 'email', 'address', 'phone', 'offline_access'],

    ProdLOGIN_REDIRECT_URI: window.location.origin + '/login/callback',
    ProdsignalRUrl: "https://maxsurvey-api.ienergy.halliburton.com/ServerRealtimeService/",
    ProdbaseUrl: "https://maxsurvey-api.ienergy.halliburton.com/api/v3",
    ProdclientUrl: "https://maxsurvey-api.ienergy.halliburton.com/api/v3",

    LOGIN_REDIRECT_URI: window.location.origin + '/login/callback',
    signalRUrl: window.location.protocol + "//" + window.location.hostname + ":52335/ServerRealtimeService/",
    baseUrl: window.location.protocol + "//" + window.location.hostname + ":52335/api/v1",
    clientUrl: window.location.protocol + "//" + window.location.hostname + "/Server/api/v3"
};
