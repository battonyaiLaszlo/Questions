import { BrowserRouter as Router, Routes, Route } from 'react-router-dom'
import './App.css'
import ClosedQuestionsList from './pages/ClosedQuestionsList'
import Layout from './Pages/Layout'
import QuestionsList from './Pages/QuesionsList'
import LoginOrRegister from './Pages/LoginOrRegister'
import QuestionDetails from './pages/QuestionDetails'
import ClosedQuestionDetails from './pages/ClosedQuestionDetails'


function App() {

  return (
    <Router>
      <Routes>
        <Route path="/" element={<LoginOrRegister/>} />
        <Route path="/kerdesek" element={<Layout/>}>
          <Route path='active' element={<QuestionsList/>}/>
          <Route path='closed' element={<ClosedQuestionsList/>}/>
          <Route path=':id/details' element={<QuestionDetails/>} />
          <Route path=':id/closedDetails' element={<ClosedQuestionDetails/>} />
        </Route>
      </Routes>
    </Router>
  )
}

export default App
