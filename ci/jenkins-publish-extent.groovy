// Jenkins pipeline snippet to run tests and archive ExtentReport.html and TestResults
// Add to your Jenkinsfile (declarative) post-build actions or as a separate stage

// Example declarative pipeline stage:
/*
stage('Test') {
  agent { label 'windows' }
  steps {
    bat 'dotnet test PlaywrightTests/PlaywrightTests.csproj --logger "trx;LogFileName=TestResults.trx"'
  }
  post {
    always {
      archiveArtifacts artifacts: 'PlaywrightTests/bin/Debug/net8.0/TestResults/**', fingerprint: true
      publishHTML([allowMissing: false, alwaysLinkToLastBuild: true, keepAll: true, reportDir: 'PlaywrightTests/bin/Debug/net8.0/TestResults', reportFiles: 'ExtentReport.html', reportName: 'Extent Report'])
      junit 'PlaywrightTests/**/TestResults/*.trx'
    }
  }
}
*/
