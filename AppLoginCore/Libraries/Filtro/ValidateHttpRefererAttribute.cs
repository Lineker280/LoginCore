using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AppLoginCore.Libraries.Filtro
{
    public class ValidateHttpRefererAttribute : Attribute, IActionFilter
    {
        public void OnActionExecuted(ActionExecutedContext context)
        {
<<<<<<< HEAD
            string referer = context.HttpContext.Request.Headers["Referer"].ToString();
            if (string.IsNullOrEmpty(referer))
            {
                context.Result = new ContentResult() { Content = "Acesso negado!" };
=======

            //Executado antes passar pelo controlador
            //Esta validação verifica se a requisição esta vindo do nosso hosto
            string referer = context.HttpContext.Request.Headers["Referer"].ToString();
            // referer = aonde o link veio ex vc pesquiso no google de onde você saiu para aonde você foi
            if (string.IsNullOrEmpty(referer))
            {
                context.Result = new ContentResult() { Content = "Acesso negado!" };

>>>>>>> ccdc19f (Dia 16)
            }
            else
            {
                Uri uri = new Uri(referer);

                string hostReferer = uri.Host;
                string hostServidor = context.HttpContext.Request.Host.Host;

                if (hostReferer != hostServidor)
                {
                    context.Result = new ContentResult() { Content = "Acesso negado!" };
                }
<<<<<<< HEAD
=======

>>>>>>> ccdc19f (Dia 16)
            }
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
<<<<<<< HEAD
           
=======
            throw new NotImplementedException();
>>>>>>> ccdc19f (Dia 16)
        }
    }
}
