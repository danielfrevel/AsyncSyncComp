#!/bin/bash

export PATH="$PATH:/home/vscode/.dotnet/tools:/opt/mssql-tools18/bin:/opt/liquibase"
export JAVA_HOME=/usr/lib/jvm/default-java
export PATH="$PATH:$JAVA_HOME/bin"

python3 -m venv /home/vscode/.venv
source /home/vscode/.venv/bin/activate

pip install --upgrade pip
pip install -r requirements.txt

# Add virtual environment activation to bashrc
echo 'source /home/vscode/.venv/bin/activate' >> /home/vscode/.bashrc

echo "✅ Tool versions:"
dotnet --version
k6 version
python --version
java -version
which sqlcmd
liquibase --version
dotnet tool list -g


