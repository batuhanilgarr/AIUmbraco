angular.module('umbraco.services').factory('AiSeoService', [
    '$http',
    'umbRequestHelper',
    function($http, umbRequestHelper) {
        return {
            // Test connection to the AI provider
            testConnection: function(endpoint, apiKey) {
                return umbRequestHelper.resourcePromise(
                    $http.post('/umbraco/backoffice/ai-seo/test-connection', {
                        endpoint: endpoint,
                        apiKey: apiKey || ''
                    })
                );
            },
            
            // Get available models from the AI provider
            getModels: function(endpoint, apiKey) {
                return umbRequestHelper.resourcePromise(
                    $http.post('/umbraco/backoffice/ai-seo/get-models', {
                        endpoint: endpoint,
                        apiKey: apiKey || ''
                    })
                );
            }
        };
    }
]);
