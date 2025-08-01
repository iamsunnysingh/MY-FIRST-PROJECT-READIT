// Wait for the DOM to be fully loaded before running the script
document.addEventListener('DOMContentLoaded', function () {
    // Check if firebaseConfig is available from _Layout.cshtml
    if (typeof window.firebaseConfig === 'undefined') {
        console.error('Firebase config not found. Make sure it is set in _Layout.cshtml');
        return;
    }

    // Initialize Firebase
    firebase.initializeApp(window.firebaseConfig);

    // Initialize and config the FirebaseUI Widget using Firebase.
    const ui = new firebaseui.auth.AuthUI(firebase.auth());

    const uiConfig = {
        callbacks: {
            signInSuccessWithAuthResult: function (authResult, redirectUrl) {
                // User successfully signed in.
                // The onAuthStateChanged observer will handle the UI update.
                return false; // Prevents redirect.
            }
        },
        signInOptions: [
            firebase.auth.GoogleAuthProvider.PROVIDER_ID
        ]
    };

    ui.start('#firebaseui-auth-container', uiConfig);

    function switchLoggedInContent(user) {
        const mainContent = document.getElementById("main-content");
        const notAllowed = document.getElementById("not-allowed");
        const authContainer = document.getElementById("firebaseui-auth-container");
        const userDisplay = document.getElementById("user");

        mainContent.style.display = user ? "block" : "none";
        notAllowed.style.display = user ? "none" : "block";
        authContainer.style.display = user ? "none" : "block";
        userDisplay.innerText = user ? `Welcome, ${user.displayName}` : '';
    }

    firebase.auth().onAuthStateChanged(function (user) {
        switchLoggedInContent(user);
    });
});
