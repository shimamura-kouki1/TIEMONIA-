using System;
using System.Collections.Generic;
public static class ServiceLocator
{
    //サービスの登録先
    private static readonly Dictionary<Type, object> _service = new Dictionary<Type, object>();

    public static void Register<T>(T service)where T : class
    {

    }
}
