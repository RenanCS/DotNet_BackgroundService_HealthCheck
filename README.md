<h1 align="center">
  Apresentação de projeto para verificação de Health Check  para Workers
  </h1>

<h4 align="center">
	🚧  Github DotNet_BackgroundService_HealthCheck ♻️ Concluído 🚀 🚧
</h4>

<p align="center">
 <a href="#-sobre-o-projeto">Sobre</a> •
 <a href="#-funcionalidades">Funcionalidades</a> •
 <a href="#-como-executar-o-projeto">Como executar</a> •
 <a href="#-tecnologias">Tecnologias</a> •
 <a href="#-problemas-encontrados">Problemas encontrados</a> •
 <a href="#user-content--licença">Licença</a>
</p>

---

## 💻 Sobre o projeto

O projeto consiste em apresentar a utilização do health check voltado para projetos com 
worker. 

Em projetos com Kubernetes, existe o processo de reinicialização dos pods, 
considerando o uso de health check, entretanto, a maioria dos desenvolvedores 
esquece de monitorar os pontos cegos como os workers que podem falhar involuntariamente.

Para detectar problemas com worker, a sugestão é realizar o monitoramento através de 
health check com liveness e readiness.

Segue a configuração utilizada para desenvolver o projeto:

✅ Arquitetura Limpa <br/>
✅ .Net 8 <br/>

---

## 🚀 Como verificar a integridade do projeto?

Para validar o liveness e readiness, basta acessar as seguintes url:


- **[Liveness](https://localhost:7036/health/live)**
- **[Readiness](https://localhost:7036/health/ready)**

### 1-BackgroundService

Este projeto utiliza um backgroundservice para receber informações de um channel 
e realizar alguma ação, conforme a necessidade do desenvolvedor.

### Compartilhamento de estado
Para compartilhar o estado do backgroundservice, foi necessário criar a interface chamada <i>IWorkerStatus</i>.

Esta interface é uma extensão para o backgroundservice, desta forma, existe uma facilidade na injeção de dependência a fim de capturar 
o estado atual do worker, bem como, podendo ter mais de um worker dentro do mesmo projeto. 
```
services.AddSingleton<IWorkerStatus, CityDataBackgroundService>(
                    sp => (CityDataBackgroundService)sp.GetServices<IHostedService>()
                        .FirstOrDefault(s => s is CityDataBackgroundService)
```

### Liveness

O Liveness serve como uma verificação para ver identificar se aplicação está rodando.

#### Quando usar? 

Dentro do orquestrador de contêiners, ele decide se é hora de reiniciar  a aplicação.
No caso do worker, verifica se a thread do mesmo está rodando.


### Readiness

O Readiness serve para saber se a aplicação está pronta para receber tráfego de dados.

#### Quando usar? 

Dentro do orquestrador de contêiners, ele decide se a aplicação pode receber tráfego de dados. 

No caso do worker, se o processamento do channel estiver enviando dados para o banco e a conexão cair, 
o worker permanece  rodando, pois o banco ainda pode se recuperar.


## ❌Problemas encontrados

Foram encontrados alguns problemas iniciais ao desenvolver o projeto, entre eles:

1-Utilização de uma interface para múltiplos workers <br/>
Para conseguir ter a informação do estado atual de cada worker, foi necessário criar uma interface 
que possa ser utilizada como extensão dos workers;

2-Como extrar insights de vida dos worker<br/>
Além da utilização padrão do health check, podemos também instalar métricas para coleta em particular 
de etapas específicas do worker, por isso, foi desenvolvido duas classes 
<i>WorkerLivenessCheck</i> e <i>WorkersHealthCheck</i>, ambas extendidas de <i>IHealthCheck</i>.

## 🛠 Tecnologias

- **[.NET](https://dotnet.microsoft.com/en-us/)**