# Proiect individual - Nagy Emese

## 1. Intrebarea

9. Ce model de embeddings, cu sau fara prefixe?

Am folosit fisierul regulament.md si primele 30 de intrebari din eval_regulament.json.

Am pastrat aceeasi strategie de chunking (sectiuni) si acelasi set de intrebari pentru toate cele trei configuratii.

## 2. Rezultatele

| Configuratia | Model | Prefixe | Recall@1 | Recall@3 | Recall@5 |
|---|---|---|---|---|---|
| C1 | embeddinggemma | Nu | 0.833 | 0.900 | 0.933 |
| C2 | nomic-embed-text | Nu | 0.767 | 0.900 | 0.933 |
| C3 | nomic-embed-text | Da | 0.667 | 0.867 | 0.900 |

Am rulat fiecare configuratie folosind optiunea 4 (Evaluare) din Biblioteca.Agent.

Pentru C3 am folosit prefixul `search_document:` la indexare si `search_query:` la cautare.

## 3. Concluzia si implementarea

Am ales configuratia C1, embeddinggemma fara prefixe, deoarece a avut cel mai bun rezultat la Recall@1 (83.3%).

La Recall@3 si Recall@5, C1 si C2 au avut aceleasi rezultate. In cazul testelor mele, folosirea prefixelor pentru nomic-embed-text nu a imbunatatit rezultatele.

Am implementat pagina Index semantic (/Admin/Index), accesibila din meniul aplicatiei.

Pe aceasta pagina se pot vedea:
- Modelul de embeddings utilizat
- Dimensiunea vectorilor (768)
- Starea prefixelor
- Numarul de fragmente indexate
- Strategia de chunking
- Rezultatele celor trei configuratii in tabel si grafice

Fisiere create sau modificate:
- Biblioteca/Program.cs
- Biblioteca/Rag/DocumentIndex.cs
- Biblioteca/Controllers/AdminController.cs
- Biblioteca/Views/Admin/Index.cshtml
- Biblioteca/Views/Shared/_Layout.cshtml

## 4. Folosirea AI

* Instrumente folosite: ChatGPT
* La ce pasi: Designul paginii Index semantic