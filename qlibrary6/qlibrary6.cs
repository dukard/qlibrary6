using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using intra_library;

namespace qlibrary6
{
    public class qfunciones6
    {
        public DataTable dt;
        public String error;

        public bool show_gal1()
        {
            funciones obj = new funciones();
            try
            {
                if (obj.conexion("cons", "select * from Tgal1 with (nolock) order by id"))
                {
                    if (obj.dt.Rows.Count < 1)
                    {
                        error = "Vacio";
                        obj.dt.Dispose();
                        obj.dt = null;
                        obj = null;
                        return false;
                    }
                    else
                    {
                        dt = obj.dt.Copy();
                        obj.dt.Dispose();
                        obj.dt = null;
                        obj = null;
                        return true;
                    }
                }
                else
                {
                    error = obj.error;
                    obj.error = null;
                    obj = null;
                    return false;
                }
            }
            catch (Exception er)
            {
                error = er.ToString();
                obj = null;
                return false;
            }
        }

        public bool show_gal2()
        {
            funciones obj = new funciones();
            try
            {
                if (obj.conexion("cons", "select * from lasfuentes2 with (nolock) order by posicion"))
                {
                    if (obj.dt.Rows.Count < 1)
                    {
                        error = "Vacio";
                        obj.dt.Dispose();
                        obj.dt = null;
                        obj = null;
                        return false;
                    }
                    else
                    {
                        dt = obj.dt.Copy();
                        obj.dt.Dispose();
                        obj.dt = null;
                        obj = null;
                        return true;
                    }
                }
                else
                {
                    error = obj.error;
                    obj.error = null;
                    obj = null;
                    return false;
                }
            }
            catch (Exception er)
            {
                error = er.ToString();
                obj = null;
                return false;
            }
        }

        public bool insert_ubi1(int counter, String fach, String croq, int pos)
        {
            funciones obj = new funciones();
            if (obj.conexion("mod", "insert into Tgal1 values('a" + (counter + 1) + fach + "' ,'a" + (counter + 1) + "b" + croq + "'," + pos + ")")) return true;
            else
            {
                error = obj.error;
                obj.error = null;
                obj = null;
                return false;
            }
        }

        public bool insert_ubi2(int pos, String fuente, String archivo)
        {
            funciones obj = new funciones();

            if (obj.conexion("mod", "insert into lasfuentes2 values('" + pos + "','" + fuente + "','" + archivo + "')")) return true;
            else
            {
                error = obj.error;
                obj.error = null;
                obj = null;
                return false;
            }
        }

        public bool delete_ubi1(int ids, String fac, String cro, int counter, int index)
        {
            funciones obj = new funciones();
            try
            {
                if (!obj.conexion("mod", "delete from Tgal1 where id=" + ids))
                {
                    error = obj.error;
                    obj.error = null;
                    obj = null;
                    return false;
                }

                existeono(fac);
                existeono(cro);

                if (obj.conexion("cons", "select * from Tgal1 with (nolock) where id > " + ids + " order by id"))
                {
                    if (obj.dt.Rows.Count < 1)
                    {
                        error = "Vacio";
                        obj.dt.Dispose();
                        obj.dt = null;
                        obj = null;
                        return false;
                    }
                    else
                    {
                        int i;
                        String arch1, arch2;
                        for (i = 0; i < obj.dt.Rows.Count; i++)
                        {
                            arch1 = "a" + index + Path.GetExtension(obj.dt.Rows[i][1].ToString());
                            arch2 = "a" + index + "b" + Path.GetExtension(obj.dt.Rows[i][2].ToString());

                            //archivos
                            File.Copy(System.Web.HttpContext.Current.Server.MapPath(@".\..\img\ubi1" + @"\" + obj.dt.Rows[i][1].ToString()), System.Web.HttpContext.Current.Server.MapPath(@".\..\img\ubi1" + @"\" + arch1));
                            File.Copy(System.Web.HttpContext.Current.Server.MapPath(@".\..\img\ubi1" + @"\" + obj.dt.Rows[i][2].ToString()), System.Web.HttpContext.Current.Server.MapPath(@".\..\img\ubi1" + @"\" + arch2));
                            existeono(obj.dt.Rows[i][1].ToString());
                            existeono(obj.dt.Rows[i][2].ToString());
                            //registros
                            if (!obj.conexion("mod", "update Tgal1 set fachada='" + arch1 + "',croquis='" + arch2 + "' where id=" + obj.dt.Rows[i][0].ToString()))
                            {
                                error = obj.error;
                                obj.error = null;
                                obj = null;
                                return false;
                            }
                            index++;
                        }

                        obj.dt.Dispose();
                        obj.dt = null;
                        obj = null;
                        return true;
                    }
                }
                else
                {
                    error = obj.error;
                    obj.error = null;
                    obj = null;
                    return false;
                }
            }
            catch (Exception er)
            {
                error = er.ToString();
                obj = null;
                return false;
            }

        }

        public bool delete_ubi2(int ids, String nombrearch)
        {
            funciones obj = new funciones();
            try
            {
                if (!obj.conexion("mod", "delete from lasfuentes2 where id=" + ids))
                {
                    error = obj.error;
                    obj.error = null;
                    obj = null;
                    return false;
                }

                existeono(nombrearch);

                return true;

            }
            catch (Exception er)
            {
                error = er.ToString();
                obj = null;
                return false;
            }

        }



        private void existeono(String arch)
        {
            if (File.Exists(System.Web.HttpContext.Current.Server.MapPath("~/img/lasfuentes/" + arch))) File.Delete(System.Web.HttpContext.Current.Server.MapPath(@".\..\img\lasfuentes" + @"\" + arch));
        }


    }
}
