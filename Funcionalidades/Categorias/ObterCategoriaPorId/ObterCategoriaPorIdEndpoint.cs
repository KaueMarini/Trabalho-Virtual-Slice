using Microsoft.AspNetCore.Builder; 
using Microsoft.AspNetCore.Http;    
using Microsoft.AspNetCore.Mvc;    

namespace AprendizadoVerticalSlice.Funcionalidades.Categorias.ObterCategoriaPorId
{
   

   
    public static class ObterCategoriaPorIdEndpoint
    {
        public static IEndpointRouteBuilder MapObterCategoriaPorId(this IEndpointRouteBuilder endpoints)
        {
          
            endpoints.MapGet("/api/categorias/{id:int}", async (
                
                [FromRoute] int id,
                [FromServices] ObterCategoriaPorIdHandler handler) =>
            {
                
                var categoria = await handler.Executar(id);

                
                if (categoria is null)
                {
                    
                    return Results.NotFound(new { Mensagem = "Categoria não encontrada." });
                }

                
                return Results.Ok(categoria);

            }) 
            .WithName("ObterCategoriaPorId")
            .WithTags("Categorias")
            .Produces<CategoriaResposta>(StatusCodes.Status200OK) 
            .Produces(StatusCodes.Status404NotFound);           

            return endpoints;
        }
    }
}