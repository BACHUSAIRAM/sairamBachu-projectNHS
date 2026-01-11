// Jenkins post-build artifact archival snippet (declarative pipeline) to archive TestResults and ExtentReport
// Add to your Jenkinsfile post section: archiveArtifacts artifacts: 'PlaywrightTests/TestResults/**', fingerprint: true

// Example usage in a declarative pipeline:
/*
post {
    always {
        archiveArtifacts artifacts: 'PlaywrightTests/TestResults/**', fingerprint: true
    }
}
*/
