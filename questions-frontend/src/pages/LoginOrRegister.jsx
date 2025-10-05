import { useState } from "react";
import axios from "../axiosConfig";
import { useNavigate } from "react-router-dom";


function LoginOrRegister() {
    const navigate = useNavigate();

    const [email, setEmail] = useState("");
    const [password, setPassword] = useState("");

    const [error, setError] = useState(null);
    const [success, setSuccess] = useState(null);

    function loginButtonClicked() {
        axios.post('/api/user/login', {
            email: email,
            password: password
        })
        .then(() => {
          console.log('Sikeres bejelentkezés!');
          setError(null);
          navigate("kerdesek/active");
        })
        .catch((error) => {
          console.error('Hiba a bejelentkezés során!');
          console.error(error);
          setError(error.response.data.message);
        });
    }
    function registerButtonClicked() {
        axios.post('/api/user/register', {
            email: email,
            password: password,
            name: email,
        })
        .then(() => {
            console.log('Sikeres regisztráció!');
            setError(null);
            setSuccess("Sikeres regisztráció, jelentkezz be!");
        })
    .catch(error => {
      console.error('Hiba a regisztáció során:', error);
        setError(error.response.data.message);
    });
  }

  return (
    <div className='p-5'>
      <div className='text-xl mb-30 font-bold'>Questions.</div>
      <div className='flex justify-center items-center'>
        <div className='bg-stone-200 w-[400px] h-[450px] rounded-[20px] p-5 text-xl'>
          <h1>Bejelentkezés</h1>
          <div className='flex justify-center items-center h-full flex-col'>
            <span>Email</span>
            <input
              type="text"
              name="email"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              className='border-1 rounded-lg'
            />

            <span>Jelszó</span>
            <input
              type="password"
              name="password"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              className='border-1 rounded-lg'
            />
            <button onClick={() => loginButtonClicked()} className='rounded-lg bg-stone-400 mt-5 p-1'>Bejelentkezés</button>
            <button onClick={() => registerButtonClicked()} className='rounded-lg bg-stone-400 mt-5 p-1'>Regisztráció</button>
            { error ? <span className="text-red-500">{error}</span> : null }
            { success ? <span className="text-green-500">{success}</span> : null }
          </div>
        </div>
      </div>
    </div>
  )
}

export default LoginOrRegister;