# Using EvoPdf Next for .NET in Amazon ECS on AWS Fargate

EvoPdf Next for .NET is a library that can be integrated into applications running in Amazon Elastic Container Service (ECS) on AWS Fargate to create and process PDF documents.

Source topic: https://www.evopdf.com/help/evopdf-next-dotnet/html/publish-to-amazon-ecs.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.sh` | Build the Container Image | 1 |
| `Sample2.Dockerfile` | Dockerfile | 29 |
| `Sample3.sh` | Build the Container Image | 1 |
| `Sample4.sh` | Push the Image to Amazon ECR | 4 |
| `Sample5.sh` | Create the Cluster and the Task Definition | 4 |
| `Sample6.json` | task.json | 17 |
| `Sample7.sh` | Create the Cluster and the Task Definition | 1 |
| `Sample8.sh` | Run the Application | 12 |
| `Sample9.sh` | Troubleshooting | 1 |

## Build the Container Image (Sample1.sh)

```bash
dotnet publish -c Release -r linux-x64 --self-contained false -o publish
```

## Dockerfile (Sample2.Dockerfile)

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:10.0

# Install the packages required by the HTML to PDF Converter
RUN apt-get update && \
    apt-get install -y \
        libnss3 \
        libatk-bridge2.0-0 \
        libcairo2 \
        libpango-1.0-0 && \
    rm -rf /var/lib/apt/lists/*

# Set the working directory
WORKDIR /app

# Copy the published application
COPY publish/ .

# Ensure execute permissions for the HTML to PDF Converter runtime
RUN chmod +x /app/evopdf_runtimes/linux-x64/native/evopdf_loadhtml

# Ensure execute permissions for the PDF Processor runtime
RUN chmod +x /app/evopdf_runtimes/linux-x64/native/evopdf_pdfprocessor

# Listen on port 8080
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

# Start the application
ENTRYPOINT ["dotnet", "MyApp.dll"]
```

## Build the Container Image (Sample3.sh)

```bash
docker build --platform linux/amd64 -t pdf-app .
```

## Push the Image to Amazon ECR (Sample4.sh)

```bash
aws ecr create-repository --repository-name pdf-app --region us-east-1
aws ecr get-login-password --region us-east-1 | docker login --username AWS --password-stdin 123456789012.dkr.ecr.us-east-1.amazonaws.com
docker tag pdf-app 123456789012.dkr.ecr.us-east-1.amazonaws.com/pdf-app:1
docker push 123456789012.dkr.ecr.us-east-1.amazonaws.com/pdf-app:1
```

## Create the Cluster and the Task Definition (Sample5.sh)

```bash
aws iam create-role --role-name ecsTaskExecutionRole --assume-role-policy-document '{"Version":"2012-10-17","Statement":[{"Effect":"Allow","Principal":{"Service":"ecs-tasks.amazonaws.com"},"Action":"sts:AssumeRole"}]}'
aws iam attach-role-policy --role-name ecsTaskExecutionRole --policy-arn arn:aws:iam::aws:policy/service-role/AmazonECSTaskExecutionRolePolicy
aws ecs create-cluster --cluster-name pdf-cluster
aws logs create-log-group --log-group-name /ecs/pdf-app
```

## task.json (Sample6.json)

```json
{
  "family": "pdf-app",
  "networkMode": "awsvpc",
  "requiresCompatibilities": ["FARGATE"],
  "cpu": "2048",
  "memory": "4096",
  "executionRoleArn": "arn:aws:iam::123456789012:role/ecsTaskExecutionRole",
  "runtimePlatform": { "cpuArchitecture": "X86_64", "operatingSystemFamily": "LINUX" },
  "containerDefinitions": [{
    "name": "pdf-app",
    "image": "123456789012.dkr.ecr.us-east-1.amazonaws.com/pdf-app:1",
    "essential": true,
    "portMappings": [{ "containerPort": 8080 }],
    "logConfiguration": { "logDriver": "awslogs", "options": {
      "awslogs-group": "/ecs/pdf-app", "awslogs-region": "us-east-1", "awslogs-stream-prefix": "pdf" } }
  }]
}
```

## Create the Cluster and the Task Definition (Sample7.sh)

```bash
aws ecs register-task-definition --cli-input-json file://task.json
```

## Run the Application (Sample8.sh)

```bash
VPC=$(aws ec2 describe-vpcs --filters Name=isDefault,Values=true --query "Vpcs[0].VpcId" --output text)
SUBNET=$(aws ec2 describe-subnets --filters Name=vpc-id,Values=$VPC Name=default-for-az,Values=true --query "Subnets[0].SubnetId" --output text)
SG=$(aws ec2 create-security-group --group-name pdf-app-sg --description "pdf-app" --vpc-id $VPC --query GroupId --output text)
aws ec2 authorize-security-group-ingress --group-id $SG --protocol tcp --port 8080 --cidr 0.0.0.0/0

TASK=$(aws ecs run-task --cluster pdf-cluster --launch-type FARGATE --task-definition pdf-app \
  --network-configuration "awsvpcConfiguration={subnets=[$SUBNET],securityGroups=[$SG],assignPublicIp=ENABLED}" \
  --query "tasks[0].taskArn" --output text)
aws ecs wait tasks-running --cluster pdf-cluster --tasks $TASK

ENI=$(aws ecs describe-tasks --cluster pdf-cluster --tasks $TASK --query "tasks[0].attachments[0].details[?name=='networkInterfaceId'].value" --output text)
aws ec2 describe-network-interfaces --network-interface-ids $ENI --query "NetworkInterfaces[0].Association.PublicIp" --output text
```

## Troubleshooting (Sample9.sh)

```bash
aws ecs describe-tasks --cluster pdf-cluster --tasks $TASK --query "tasks[0].stoppedReason"
```
