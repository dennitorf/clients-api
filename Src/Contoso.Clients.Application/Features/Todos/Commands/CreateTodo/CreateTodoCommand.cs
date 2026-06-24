using Contoso.Clients.Application.Features.Todos.Queries.GetAllTodos;
using MediatR;

namespace Contoso.Clients.Application.Features.Todos.Commands.CreateTodo
{
    public class CreateTodoCommand : IRequest<TodoDto>
    {
        public string Name { set; get; }
    }
}
