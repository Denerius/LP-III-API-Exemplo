var builder = WebApplication.CreateBuilder(args);      //preparandoo   o ambiente da apliccccao, criando o builder para configurar a aplicação. O builder é responsável por configurar os serviços, middlewares e outras opções da

builder.WebHost.UseUrls("http://localhost:8000");    //direcionando a aplicação para rodar na porta 8000, para evitar conflitos com outras aplicações que possam estar rodando na porta 5000 (porta padrão

var app = builder.Build();    //construindo a aplicação com as configurações definidas no builder. O método Build() é chamado para criar uma instância da aplicação com base nas configurações fornecidas.

app.MapGet("/", () => "API Funcionando...");      //criando uma rota GET    para a pasta raiz / que retorna a mensagem "APi FUncionando..." quando acessada. O método MapGet() é usado para mapear uma rota GET para um manipulador de solicitação específico.
app.MapGet("/saudação", () => new  {mensagem = "Olá, mundo!"});    //cria um Get para a pasta /saudação que retorna um objeto JSON com a mensagem "Olá, mundo!". O método MapGet() é usado para mapear a rota GET para um manipulador de solicitação que retorna um objeto anônimo contendo a mensagem.
app.MapGet("/soma", () => new {mensagem = 14 + 25});
app.MapGet("/sub", () => new {mensagem = 14 - 25});
app.MapGet("/multi", () => new {mensagem = 14 * 25});
app.MapGet("/div", () => new {mensagem = 14 / 25});

app.MapGet("/sub/{a}/{b}",(int a, int b) =>   a - b);
app.MapGet("/multi/{a}/{b}",(int a, int b) =>  a * b);
app.MapGet("/div/{a}/{b}",(int a, int b) =>  a / b);
app.MapGet("/soma/{a}/{b}",(int a, int b) => a + b);

app.Run();      //inicia a ouvir as  solicitações http e processar as requisições recebidas. O método Run() é chamado para iniciar o servidor web e permitir que a aplicação responda às solicitações dos clientes.debug