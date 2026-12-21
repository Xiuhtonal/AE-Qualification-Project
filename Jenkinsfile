pipeline {
	agent any
	stages {
		stage('Setup') {
			steps {
				echo 'Setting up build'
				sh 'dotnet restore'
				sh 'dotnet build'
			}
		}
		stage('Run') {
			steps {
				echo 'Running TCs'
				sh 'dotnet test'
			}
		}
	}
}