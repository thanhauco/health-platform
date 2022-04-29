function loadDicom(studyId) {
    cornerstone.enable(document.getElementById('dicomImage'));
    cornerstone.loadImage('wadouri:' + studyId).then(function(image) {
        cornerstone.displayImage(document.getElementById('dicomImage'), image);
    });
}