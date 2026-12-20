using System;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using QLTV.Business;
using QLTV.Business.Services;
using QLTV.DataAccess;
using QLTV.DataAccess.Repositories;
using QLTV.WinForms.Forms;

namespace QLTV.WinForms
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var services = new ServiceCollection();
            ConfigureServices(services);
            ServiceProvider provider = services.BuildServiceProvider();

            // Dang nhap -> form chinh; neu dang xuat thi quay lai man hinh dang nhap
            while (true)
            {
                using (var login = provider.GetRequiredService<FormLogin>())
                {
                    if (login.ShowDialog() != DialogResult.OK) return;
                }
                var main = provider.GetRequiredService<FormMain>();
                Application.Run(main);
                if (!main.LoggedOut) return;
            }
        }

        /// <summary>
        /// Dang ky cac thanh phan vao DI container (Dependency Injection):
        /// DataAccess -> Business -> View. Moi lop chi nhan interface qua constructor.
        /// </summary>
        public static void ConfigureServices(IServiceCollection services)
        {
            // Tang DataAccess: ung dung desktop mot nguoi dung nen dung chung mot DbContext
            services.AddSingleton<QLTVDBContext>(sp => new QLTVDBContext(
                new DbContextOptionsBuilder<QLTVDBContext>().UseSqlServer(QLTVDBContext.DefaultConnectionString).Options));
            services.AddSingleton<IUnitOfWork, EfUnitOfWork>();

            // Tang Business
            services.AddSingleton<UserSession>();
            services.AddTransient<IAuthService, AuthService>();
            services.AddTransient<ICategoryService, CategoryService>();
            services.AddTransient<IBookService, BookService>();
            services.AddTransient<IImportService, ImportService>();
            services.AddTransient<IReaderService, ReaderService>();
            services.AddTransient<IBorrowService, BorrowService>();
            services.AddTransient<IReportService, ReportService>();

            // Tang View
            services.AddTransient<FormLogin>();
            services.AddTransient<FormChangePassword>();
            services.AddTransient<FormMain>();
            services.AddTransient<CategoryControl>();
            services.AddTransient<BookControl>();
            services.AddTransient<ImportControl>();
            services.AddTransient<ReaderControl>();
            services.AddTransient<BorrowControl>();
            services.AddTransient<ReportControl>();
        }
    }
}
