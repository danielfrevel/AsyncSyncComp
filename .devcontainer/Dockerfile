# Use .NET 8.0 SDK as base image (LTS version)
FROM mcr.microsoft.com/dotnet/sdk:8.0

# Install system dependencies including Java for Liquibase
RUN apt-get update && apt-get install -y \
    curl \
    wget \
    git \
    gnupg \
    software-properties-common \
    python3 \
    python3-venv \
    python3-pip \
    python3-full \
    pipx \
    default-jre \
    default-jdk \
    && rm -rf /var/lib/apt/lists/*

# Create symlink for python
RUN ln -s /usr/bin/python3 /usr/bin/python

# Set JAVA_HOME environment variable
ENV JAVA_HOME=/usr/lib/jvm/default-java
ENV PATH="$PATH:$JAVA_HOME/bin"

# Create non-root user first
ARG USERNAME=vscode
ARG USER_UID=1000
ARG USER_GID=$USER_UID

RUN groupadd --gid $USER_GID $USERNAME \
    && useradd --uid $USER_UID --gid $USER_GID -m $USERNAME \
    && apt-get update \
    && apt-get install -y sudo \
    && echo $USERNAME ALL=\(root\) NOPASSWD:ALL > /etc/sudoers.d/$USERNAME \
    && chmod 0440 /etc/sudoers.d/$USERNAME \
    && rm -rf /var/lib/apt/lists/*

# Install SQL Server tools
RUN curl -sSL https://packages.microsoft.com/keys/microsoft.asc | gpg --dearmor | tee /etc/apt/trusted.gpg.d/microsoft.gpg > /dev/null \
    && echo "deb [arch=amd64,arm64,armhf] https://packages.microsoft.com/ubuntu/22.04/prod jammy main" > /etc/apt/sources.list.d/mssql-release.list \
    && apt-get update \
    && ACCEPT_EULA=Y apt-get install -y msodbcsql18 unixodbc-dev \
    && rm -rf /var/lib/apt/lists/*


RUN curl https://packages.microsoft.com/keys/microsoft.asc | sudo tee /etc/apt/trusted.gpg.d/microsoft.asc

RUN add-apt-repository "$(wget -qO- https://packages.microsoft.com/config/ubuntu/20.04/prod.list)"

RUN apt-get update
RUN apt-get install sqlcmd



# Install k6
RUN gpg -k \
    && gpg --no-default-keyring --keyring /usr/share/keyrings/k6-archive-keyring.gpg --keyserver hkp://keyserver.ubuntu.com:80 --recv-keys C5AD17C747E3415A3642D57D77C6C491D6AC1D69 \
    && echo "deb [signed-by=/usr/share/keyrings/k6-archive-keyring.gpg] https://dl.k6.io/deb stable main" | tee /etc/apt/sources.list.d/k6.list \
    && apt-get update \
    && apt-get install -y k6 \
    && rm -rf /var/lib/apt/lists/*

# Install dotnet global tools
RUN dotnet tool install -g dotnet-counters

# Install Liquibase
RUN LIQUIBASE_VERSION="4.25.1" \
    && wget -q "https://github.com/liquibase/liquibase/releases/download/v${LIQUIBASE_VERSION}/liquibase-${LIQUIBASE_VERSION}.tar.gz" -O /tmp/liquibase.tar.gz \
    && mkdir -p /opt/liquibase \
    && tar -xzf /tmp/liquibase.tar.gz -C /opt/liquibase \
    && chmod +x /opt/liquibase/liquibase \
    && ln -sf /opt/liquibase/liquibase /usr/local/bin/liquibase \
    && rm /tmp/liquibase.tar.gz

# Create directory for JDBC drivers and download SQL Server JDBC driver
RUN mkdir -p /opt/liquibase/lib \
    && wget -q "https://repo1.maven.org/maven2/com/microsoft/sqlserver/mssql-jdbc/12.8.1.jre8/mssql-jdbc-12.8.1.jre8.jar" \
    -O /opt/liquibase/lib/mssql-jdbc-12.8.1.jre8.jar

# Set PATH for tools in vscode user's bashrc
RUN echo 'export PATH="$PATH:/home/vscode/.dotnet/tools:/opt/mssql-tools18/bin:/opt/liquibase"' >> /home/vscode/.bashrc \
    && echo 'export JAVA_HOME=/usr/lib/jvm/default-java' >> /home/vscode/.bashrc \
    && echo 'export PATH="$PATH:$JAVA_HOME/bin"' >> /home/vscode/.bashrc

# Create virtual environment directory with proper ownership
RUN mkdir -p /home/vscode/.venv && chown -R $USERNAME:$USERNAME /home/vscode/.venv

USER $USERNAME