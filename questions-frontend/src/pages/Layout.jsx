import { Outlet, NavLink, useNavigate } from "react-router-dom";
import axios from "../axiosConfig";

function Layout() {

    const navigate = useNavigate();

    function logout() {
        axios.post('/api/user/logout')
        .then((response) => {
            console.log(response);
            navigate("/");
        })
        .catch((error) => {
            console.error(error);
        })
    }

    return (
        <>
            <div className="h-[100px] bg-stone-400 flex justify-between p-5">
                <nav className="h-full flex items-center">
                    <NavLink 
                        to="active" 
                        className={({ isActive }) => 
                            isActive 
                                ? "mr-5 border-1 px-2 rounded-lg"  
                                : "mr-5 border-1 border-transparent"
                        }
                    >
                        Aktív kérdések
                    </NavLink>
                    <NavLink 
                        to="closed" 
                        className={({ isActive }) => 
                            isActive 
                                ? "border-1 px-2 rounded-lg"  
                                : "border-1 border-transparent"
                        }
                    >
                        Lezárt kérdések
                    </NavLink>
                </nav>
                <div className="h-full flex">
                    <button onClick={logout}>Kijelentkezés</button>
                </div>
            </div>
            <Outlet/>
        </>
    )
}

export default Layout;