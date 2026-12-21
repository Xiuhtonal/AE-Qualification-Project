pipeline {
	agent any
	stages {
		stage('Build Dotnet')
			steps {
				sh 'dotnet build'
			}
		stage('Run tests')
			steps {
				sh 'dotnet test'
			}
	}
}