// Register the angular module
angular.module('umbraco').requires.push('umbraco.services');

// Initialize the Angular module
angular.module('umbraco').config([
    '$routeProvider',
    function($routeProvider) {
        $routeProvider.when('/ai-seo', {
            templateUrl: '/App_Plugins/AiSeo/dashboard.html',
            controller: 'AiSeo.DashboardController',
            controllerAs: 'vm'
        });
    }
]);

// Add translations if needed
angular.module('umbraco').run([
    'eventsService',
    function(eventsService) {
        // You can add any initialization code here if needed
    }
]);
