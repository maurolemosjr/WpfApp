Entidades e Regras de Negócio



1. Pessoa



o Id: preenchimento automático (somente leitura)

o Nome: obrigatório | campo de pesquisa

o CPF: obrigatório | validar CPF | campo de pesquisa

o Endereço: opcional



2. Produto



o Id: preenchimento automático (somente leitura)

o Nome: obrigatório | campo de pesquisa

o Código: obrigatório | campo de pesquisa

o Valor: obrigatório | pesquisa por faixa (valor inicial e final)



3. Pedido



o Id: preenchimento automático (somente leitura)

o Pessoa: obrigatório (relacionamento)

o Produtos: obrigatório (lista de produtos com quantidade)

o Valor Total: calculado automaticamente

o Data da Venda: preenchido automaticamente com a data atual

o Forma de Pagamento: obrigatório (dinheiro, cartão, boleto)

o Status: preenchido automaticamente como “Pendente”; pode ser alterado para “Pago”, “Enviado” ou “Recebido”



Requisitos Técnicos



1. Persistência de Dados



o Os dados devem ser armazenados em arquivos XML ou JSON

o A manipulação dos dados deve ser feita utilizando LINQ



2. Interface Gráfica



 A aplicação deve conter três telas principais:

o Cadastro de Pessoas

o Cadastro de Produtos

o Cadastro de Pedidos



3\. Funcionalidades por Tela



a. Tela de Pessoas

o Filtros: Nome, CPF

o Grid com todos os registros

o Ações: Incluir, Editar, Salvar, Excluir

o Botão: Incluir Pedido

o Abre a tela de pedidos vinculada à pessoa

o Permite adicionar múltiplos produtos com quantidade

o Botão Finalizar Pedido:

o Calcula o valor total

o Define status como “Pendente”

o Salva o pedido

o Se sair da tela sem finalizar, o pedido é descartado

o Após finalizado, o pedido não pode ser alterado

o Grid de Pedidos da Pessoa:

o Campos: Data da Venda, Valor Total, Forma de Pagamento, Status

o Ações por linha:

o Marcar como Pago

o Marcar como Enviado

o Marcar como Recebido

o Filtros adicionais:

o Mostrar apenas pedidos entregues

o Mostrar apenas pedidos pagos

o Mostrar apenas pedidos pendentes de pagamento



b. Tela de Produtos



o Filtros: Nome, Código, Faixa de Valor

o Grid com todos os registros

o Ações: Incluir, Editar, Salvar, Excluir



c. Tela de Pedidos



o Seleção de Pessoa

o Adição de múltiplos produtos com quantidade

o Cálculo automático do valor total

o Seleção da forma de pagamento

o Botão Finalizar (salva e bloqueia edição)

