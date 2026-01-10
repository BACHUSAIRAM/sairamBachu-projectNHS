// Example Jenkinsfile integrating tests and publishing ExtentReport
pipeline {
  agent any
  parameters {
    choice(name: 'TEST_ENVIRONMENT', choices: ['local','dev','staging','prod'], description: 'Test environment')
    choice(name: 'BROWSER', choices: ['chrome','firefox','msedge','multi'], description: 'Browser or multi')
  }
  stages {
    stage('Checkout') {
      steps {
        checkout scm
      }
    }
    stage('Test') {
      agent { label 'windows' }
      steps {
        script {
          def envName = params.TEST_ENVIRONMENT
          def browserParam = params.BROWSER
          if (browserParam == 'multi') {
            bat 'set PLAYWRIGHT_MULTIBROWSER=true'
          } else {
            bat "set PLAYWRIGHT_BROWSER=${browserParam}"
          }
          bat 'dotnet restore'
          bat 'dotnet test PlaywrightTests/PlaywrightTests.csproj --logger "trx;LogFileName=TestResults.trx"'
        }
      }
      post {
        always {
          archiveArtifacts artifacts: 'PlaywrightTests/bin/Debug/net8.0/TestResults/**', fingerprint: true
          junit allowEmptyResults: true, testResults: 'PlaywrightTests/**/TestResults/*.trx'
          publishHTML target: [reportDir: 'PlaywrightTests/bin/Debug/net8.0/TestResults', reportFiles: 'ExtentReport.html', reportName: 'Extent Report']

          // Compress and cleanup older runs to save disk space
          script {
            def keep = 5
            def root = "PlaywrightTests/bin/Debug/net8.0/TestResults"
            bat "powershell -NoLogo -NoProfile -ExecutionPolicy Bypass -File ci\\cleanup-and-compress.ps1 -root '${root}' -keep ${keep}"
          }
        }
      }
    }
  }
}
