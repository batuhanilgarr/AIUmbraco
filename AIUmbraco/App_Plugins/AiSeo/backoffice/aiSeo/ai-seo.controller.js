angular.module('umbraco').controller('AiSeo.DashboardController', [
    '$scope',
    'AiSeoService',
    'notificationsService',
    function ($scope, aiSeoService, notificationsService) {
        var vm = this;
        
        // Initialize variables
        vm.provider = 'ollama';
        vm.settings = {
            endpoint: 'http://localhost:11434/api/tags',
            apiKey: ''
        };
        vm.isTesting = false;
        vm.isLoadingModels = false;
        vm.connectionSuccess = false;
        vm.connectionError = null;
        vm.models = [];

        // Update endpoint based on provider
        vm.providerChanged = function() {
            if (vm.provider === 'ollama') {
                vm.settings.endpoint = 'http://localhost:11434/api/tags';
            } else if (vm.provider === 'openai') {
                vm.settings.endpoint = 'https://api.openai.com/v1/models';
            } else {
                vm.settings.endpoint = '';
            }
            vm.connectionSuccess = false;
            vm.connectionError = null;
            vm.models = [];
        };

        // Test connection to the AI provider
        vm.testConnection = function() {
            if (!vm.settings.endpoint) return;
            
            vm.isTesting = true;
            vm.connectionSuccess = false;
            vm.connectionError = null;

            aiSeoService.testConnection(vm.settings.endpoint, vm.settings.apiKey)
                .then(function(response) {
                    // The response is the boolean value directly
                    if (response) {
                        vm.connectionSuccess = true;
                        notificationsService.success('Success', 'Successfully connected to the AI provider!');
                    } else {
                        vm.connectionError = 'Failed to connect to the AI provider. Please check your settings.';
                        notificationsService.error('Error', 'Failed to connect to the AI provider.');
                    }
                })
                .catch(function(error) {
                    console.error('Connection test failed:', error);
                    vm.connectionError = error.data || 'An error occurred while testing the connection.';
                    notificationsService.error('Error', 'Failed to connect to the AI provider.');
                })
                .finally(function() {
                    vm.isTesting = false;
                });
        };

        // Load available models
        vm.loadModels = function() {
            if (!vm.settings.endpoint) return;
            
            vm.isLoadingModels = true;
            vm.models = [];

            aiSeoService.getModels(vm.settings.endpoint, vm.settings.apiKey)
                .then(function(response) {
                    // The response is the array of models directly
                    if (Array.isArray(response)) {
                        vm.models = response;
                        if (vm.models.length === 0) {
                            notificationsService.warning('No Models', 'No models found for the specified endpoint.');
                        } else {
                            notificationsService.success('Success', `Found ${vm.models.length} models.`);
                            console.log('Loaded models:', vm.models);
                        }
                    } else {
                        console.error('Unexpected response format:', response);
                        notificationsService.error('Error', 'Unexpected response format from the server.');
                    }
                })
                .catch(function(error) {
                    console.error('Failed to load models:', error);
                    var errorMessage = error.data || error.statusText || 'Failed to load models. Please check your settings and try again.';
                    vm.connectionError = errorMessage;
                    notificationsService.error('Error', errorMessage);
                })
                .finally(function() {
                    vm.isLoadingModels = false;
                });
        };
    }
]);
