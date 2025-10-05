import axios from "axios";

// Az alap URL beállítása
axios.defaults.baseURL = 'http://localhost:5228'; // Backend URL
axios.defaults.withCredentials = true;  // Cookie-k küldése minden kérésnél

export default axios;