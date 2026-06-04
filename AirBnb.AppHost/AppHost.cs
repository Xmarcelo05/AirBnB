var builder = DistributedApplication.CreateBuilder(args);
var redis = builder
.AddRedis("ServidorRedis")
.WithLifetime(ContainerLifetime.Persistent);

var postgres = builder
.AddPostgres("ServidorPostgres")
.WaitFor(redis)
.WithLifetime(ContainerLifetime.Persistent)
.WithPgAdmin(pg=>pg
.WithLifetime(ContainerLifetime.Persistent)
.WithHostPort(5555))
.AddDatabase("dbPostgres");

var kafka = builder
.AddKafka("ServidorKafka")
.WaitFor(postgres)
.WithLifetime(ContainerLifetime.Persistent);


_ = builder
.AddSqlServer("ServidorSqlServer")
.WaitFor(kafka)
.WithLifetime(ContainerLifetime.Persistent)
.AddDatabase("dbSqlServer");


builder.Build().Run();