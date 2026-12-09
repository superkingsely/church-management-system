<!-- rebuild img -->
docker build -t webapipract-api:latest .

<!-- renove container -->
docker rm -f my-api

<!-- create new container -->
docker run -d --name my-api -p 10000:10000 webapipract-api:latest

<!-- stop a container -->
$ docker stop 7ebe82d68cb3

% remove container
$ docker rm 7ebe82d68cb3

<!-- check if container is runing -->
$ docker logs my-api

% check if docker engin is running
docker version