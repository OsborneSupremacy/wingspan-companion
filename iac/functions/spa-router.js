// Serves index.html for the SPA's routes, such as /game. Paths with a dot in the last segment are
// files, so a missing one stays a 404.
//
// This isn't done with custom error responses because those apply to the whole distribution, and would
// turn the API's 404s into a 200 with a web page in it.
function handler(event) {
    var request = event.request;
    var lastSegment = request.uri.substring(request.uri.lastIndexOf('/') + 1);

    if (lastSegment.indexOf('.') === -1) {
        request.uri = '/index.html';
    }

    return request;
}
