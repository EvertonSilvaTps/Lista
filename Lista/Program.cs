using Lista;

//List<Contato> contatos = new List<Contato>();

//contatos.Add(new Contato());
//contatos.Remove(new Contato());
//contatos.Capacity = 100;

//Queue<Contato> fila = new Queue();  // Fila

//Stack<string> controle = new Stack();  // Pilha


ListaContato contatos = new ListaContato();

Contato c1 = new Contato() { Nome = "Alice", Telefone = "1234-5678" };
Contato c2 = new Contato() { Nome = "Carlos", Telefone = "2345-6789" };
Contato c3 = new Contato() { Nome = "Bruno", Telefone = "2345-6789" };
Contato c4 = new Contato() { Nome = "Zulmira", Telefone = "2345-6789" };


contatos.InserirContato(c4);
contatos.InserirContato(c2);
contatos.InserirContato(c3);
contatos.InserirContato(c1);


List<Contato> listaNova = new List<Contato>();

listaNova.AddRange(new Contato[] { c1, c2, c3, c4 });
