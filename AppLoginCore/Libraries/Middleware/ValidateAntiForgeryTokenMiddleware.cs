using Microsoft.AspNetCore.Antiforgery;

namespace AppLoginCore.Libraries.Middleware
{
<<<<<<< HEAD

=======
>>>>>>> ccdc19f (Dia 16)
    public class ValidateAntiForgeryTokenMiddleware
    {
        private RequestDelegate _next;
        private IAntiforgery _antiforgery;

        public ValidateAntiForgeryTokenMiddleware(RequestDelegate next, IAntiforgery antiforgery)
        {
            _next = next;
            _antiforgery = antiforgery;
        }
<<<<<<< HEAD

=======
>>>>>>> ccdc19f (Dia 16)
        public async Task Invoke(HttpContext context)
        {
            if (HttpMethods.IsPost(context.Request.Method))
            {
<<<<<<< HEAD
                await _antiforegy.ValidateRequestAnsyc(context);
            }

=======
                await _antiforgery.ValidateRequestAsync(context);
            }
>>>>>>> ccdc19f (Dia 16)
            await _next(context);
        }
    }
}
