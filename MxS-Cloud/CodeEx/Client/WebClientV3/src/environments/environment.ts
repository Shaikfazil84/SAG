// export const environment = {
//     userauthentication : true,
//     pkce: true,
//     ISSUER: 'https://myappstest.halliburton.com/oauth2/default',
//     CLIENT_ID: '0oa1lkvhinueYqcQm0h8',
//     LOGIN_REDIRECT_URI: window.location.origin + '/login/callback',
//     scopes: ['openid', 'profile', 'email', 'address', 'phone', 'offline_access'],
// };
export const environment = {
    userauthentication : true,
    pkce: true,
    ISSUER: 'https://myappstest.halliburton.com/oauth2/default',
    CLIENT_ID: '0oa1lkvhinueYqcQm0h8',
    LOGIN_REDIRECT_URI: window.location.origin + '/login/callback',
    scopes: ['openid', 'profile', 'email', 'address', 'phone', 'offline_access'],
    signalRUrl: window.location.protocol + "//" + window.location.hostname + ":52302/ServerRealtimeService",
    baseUrl: window.location.protocol + "//" + window.location.hostname +":52302/api/v3",
    clientUrl : window.location.protocol + "//" + window.location.hostname +"/Server/api/v3",
    reportServerUrl : window.location.protocol + "//" + window.location.hostname +":52320/api/v1", 
    localServer: "http://localhost:52302/api/v3",
    localSignalRUrl: "http://localhost:52302/ServerRealtimeService",
    isLogEnabled : true,
    // BGS/IFR default website only. Credentials are held server-side and must never be bundled here.
    BgsObservatoryUrl: 'http://www.geomag.bgs.ac.uk/IIFR/sperry/IFRdata/',
    // legacy alias
    url: 'http://www.geomag.bgs.ac.uk/IIFR/sperry/IFRdata/',
    
    userState: {
        debounceTime: 1500,
        autoSaveInterval: 3000,
        cleanupCheckIntervalDays: 1,
        cleanupAgeDays: 90
    }
};
