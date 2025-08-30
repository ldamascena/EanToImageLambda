# EanToImageLambda

Este projeto é uma **AWS Lambda** em **.NET 9** que recebe um **EAN** de produto, busca informações do produto e retorna uma imagem relacionada. Ele utiliza **DynamoDB**, **Parameter Store**, integração com **Unsplash** e validação de entrada com **FluentValidation**.

---

## Tecnologias e Bibliotecas

- **.NET 9 / ASP.NET Core Minimal API**  
  Estrutura minimalista para criar APIs simples e rápidas, ideal para Lambda HTTP endpoints.

- **AWS Lambda Hosting** (`AddAWSLambdaHosting`)  
  Permite que a aplicação seja hospedada diretamente como uma função Lambda usando o trigger **HTTP API**.

- **Amazon.DynamoDBv2**  
  Biblioteca oficial da AWS para interagir com o DynamoDB, onde os produtos são armazenados.

- **Amazon.SimpleSystemsManagement (SSM / Parameter Store)**  
  Permite armazenar e recuperar configurações sensíveis como tokens, chaves de API e secrets de forma segura.

- **FluentValidation**  
  Biblioteca para validar objetos de entrada de forma elegante e estruturada.

- **HttpClient**  
  Usado para fazer requisições externas, por exemplo, para buscar imagens no Unsplash ou consultar um serviço EAN.

- **Serviços personalizados**:  
  - `IParameterStoreService` / `ParameterStoreService` → Abstração para ler parâmetros do Parameter Store.  
  - `IEanLookupService` / `EanLookupService` → Busca o nome do produto a partir do EAN.  
  - `IUnsplashImageService` / `UnsplashImageService` → Busca a URL de uma imagem do produto no Unsplash.  
  - `IDynamoDbService` / `DynamoDbService` → Abstração para salvar e consultar produtos no DynamoDB.

---

## Endpoints

### POST `/product`

Recebe um JSON com o **EAN** do produto e retorna o produto com nome e URL da imagem.  

#### Request

```json
{
  "ean": "1234567890123"
}

Response 200 OK
{
  "ean": "1234567890123",
  "name": "Nome do Produto",
  "imageUrl": "https://imagem.unsplash.com/..."
}

```Response 404 Not Found
{
  "message": "Product not found for the provided EAN."
}

```Response 400 Bad Request (validação)
[
  {
    "field": "Ean",
    "error": "O EAN é obrigatório"
  }
]