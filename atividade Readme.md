# Documentação para app de automoção residencial.
- Nome do aplicativo: Gotaurio
- Versão: 1.0
- Data: 13/05/2026
- Autores: Antonio Raquita(114.060),Ruan Renato Fernandes Oliveira (114.029), Caio Fernandes Neves (114.031).

##  Loja Gotaurio
 A loja gotaurio é especializada em vendas de lampadas inteligentes, portas digitais, trancas eletronicas e sendo a principal empresa de fechaduras e lampadas do Brasil.
## Projeto AutoVolt
 O projeto deve criar um sistema que consiste em automatizar todos os interruptores da loja em somente um app de celular para desligar as luzes de toda loja, para trancar automaticamente as portas, e por último mas não menos importante ligar o alarme da loja.
## Como será feito
 Para criar o app vamos utilizar uma abordagem híbrida para otimizar tempo,custo, e garantir que o app funcione em Android e IOS.
 ### Framework/Linguagem Frontend
 - Flutter =
Essa linguagem será utilizada para a criação de interfaces fluidas e capacidade de controlar dispositivos via Bluetooth e Wi-Fi de forma consistente em ambos os sistemas.
- React Native = 
 Essa linguagem vai permitir utilizar bibliotecas JavaScript existentes para comunicação MQTT, Wi-Fi e Bluetooth.
- Kotlin =
 Se a prioridade máxima for performance extrema, acesso a baixo nível de hardware ou uso intenso de processamento local, o desenvolvimento nativo é superior, embora mais caro.
 *Em resumo essas são as linguagens de frontend que podem ser utilizada.*
 ### Frameworks/Linguagem Backend
 - MQTT (Message Queuing Telemetry Transport) =
  O padrão ouro para IoT. Leve e rápido para enviar comandos como "trancar porta" ou "ligar luz".
- HTTP/REST API =
 Útil para interagir com servidores web (ex: Node.js) que controlam os dispositivos.
 - Home Assistant =
  Uma plataforma de código aberto que pode servir como hub central. Seu app pode se conectar ao API do Home Assistant para controlar tudo (luzes, sensores de alarme).
  *Em resumo essas são as Linguagens backends que podem ser utilizadas*
### Hardware necessário 
- ESP32 / NodeMCU (Arduino) =
 Microcontroladores Wi-Fi baratos para criar interruptores, sensores de porta e sirenes.
- Módulos de Relé =
 Para controlar cargas de alta voltagem (lâmpadas, motores) via ESP32.
## Como vai ser feito a execução
Iremos definir o hardware com o **ESP32** para receber os cmandos do wi-fi,usar **MQQT** para publicar mensagens nos tópicos e configura-lo, desenvolver a interface para criar botões Ligar", "Desligar", "Trancar", "Armar Alarme", e configurar o app para que as ações sejam feitas de forma auomatica.
## Banco de Dados
Servirá para armazenar usuários, dispositivos, events,etc.
As principais entidades do sistema serão = Usuário, Dispositivo,Ambiente,Automoção e Eventos.
## Para ficar mais fácil a vizualização de como será o projeto: 
| Tecnologia | Finalidade |
|---|---|
| Flutter | Cria os botões e telas do aplicativo para o usuario. |
| MQTT | Envia o comando do aplicativo para o dispositivo fisico via wifi. |
|PostgreSQL | Banco de dados |
| HiveMQ | Recebe o comando do celular e repassa com sgurança para o hardware correto. |
| Arduino WI-FI| Processa o comando digital recebido e ativa os componentes físicos. |
| Módulos de Relé | Executam a ação fisíca de ligar,desligar,trancar ou destravar. |
## Para mais informações 
[Acessar Gotaurio.com.br](https://www.Gotaurio.com.br)
## Fluxo do Sistema

```txt
Flutter
   ↓
MQTT
   ↓
HiveMQ
   ↓
Arduino WI-FI
   ↓
Modulos de Relé
   ↓
PostgreSQL

```

---