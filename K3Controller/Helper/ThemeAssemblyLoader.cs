using System;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace DiyDevExpress.Xpf.BarisControl.K3Controller.Helper
{
    /// <summary>
    /// 从主程序集内嵌资源加载 DevExpress 主题程序集。
    /// </summary>
    public static class ThemeAssemblyLoader
    {
        private const string ThemeAssemblyName = "DevExpress.Xpf.Themes.BarisWin11Light.v23.1";
        private const string ResourceName = "DiyDevExpress.Xpf.BarisControl.Embedded.DevExpress.Xpf.Themes.BarisWin11Light.v23.1.dll";
        private static readonly object SyncLock = new object();
        private static Assembly _themeAssembly;

        [ModuleInitializer]
        internal static void RegisterResolver()
        {
            AppDomain.CurrentDomain.AssemblyResolve += OnAssemblyResolve;
        }

        /// <summary>
        /// 在加载主题之前调用可确保本程序集已加载、解析器已注册。
        /// </summary>
        public static void Initialize()
        {
        }

        private static Assembly OnAssemblyResolve(object sender, ResolveEventArgs args)
        {
            if (!string.Equals(new AssemblyName(args.Name).Name, ThemeAssemblyName, StringComparison.Ordinal))
            {
                return null;
            }

            if (_themeAssembly != null)
            {
                return _themeAssembly;
            }

            lock (SyncLock)
            {
                if (_themeAssembly != null)
                {
                    return _themeAssembly;
                }

                using (var stream = typeof(ThemeAssemblyLoader).Assembly.GetManifestResourceStream(ResourceName))
                {
                    if (stream == null)
                    {
                        return null;
                    }

                    using (var buffer = new MemoryStream())
                    {
                        stream.CopyTo(buffer);
                        _themeAssembly = Assembly.Load(buffer.ToArray());
                    }
                }
            }

            return _themeAssembly;
        }
    }
}
