import { useEffect, useState } from "react";
import { useParams, useNavigate } from "react-router-dom";
import axios from "../axiosConfig";

function QuestionDetails() {
    const navigate = useNavigate();
    const { id } = useParams();
    useEffect(() => {
        axios.get(`/api/Visitor/questions/${id}/details`)
        .then((response) => {
            setError(null);
            console.log(response.data.question.text)
            setQuestion(response.data.question)
            setAnswers(response.data.answers)
        })
        .catch(error => {
            console.error(error);
            setError("A keresett oldal nem található!")
        })
    }, [id])

    const [error, setError] = useState(null);
    const [question, setQuestion] = useState({
        id: 0,
        text: "",
        startDate: "",
        endDate: "",
        minAnswers: 0,
        maxAnswers: 0
    });

    const [answers, setAnswers] = useState([{
        id: 0,
        text: ""
    }]);
    const [activatedAnswersIds, setActivatedAnswersIds] = useState([]);

    function answerClicked(id) {
        if (activatedAnswersIds.includes(id)) {
            setActivatedAnswersIds(activatedAnswersIds.filter(aId => aId != id ))
        } else if (activatedAnswersIds.length < question.maxAnswers) {
            setActivatedAnswersIds([...activatedAnswersIds, id]);
        }
    }

    function saveClicked() {
        console.log(activatedAnswersIds);
        if (activatedAnswersIds.length < question.minAnswers) {
            setError(`Minimum ${question.minAnswers} db választ meg kell jelölni!`);
            return;
        }

        axios.post('api/Visitor/answer', {
            answerIds: activatedAnswersIds,
            questionId: question.id
        })
        .then(() => {
            navigate('/kerdesek/active')
        })
        .catch(error => {
            setError(error.message)
        })
    }

    return (
        !error ?
        <div className="p-5">
            <h1 className="text-center text-[30px] font-bold mb-5">{question.text}</h1>
            <span>Minimum válaszok száma: <span className="font-bold">{question.minAnswers}</span></span><br />
            <span>Maximum válaszok száma: <span className="font-bold">{question.maxAnswers}</span></span><br />
            <span>Választott válaszok száma: <span className="font-bold">{activatedAnswersIds.length}</span></span><br />
            {
                answers.map(answer => {
                    let divStyle = "bg-stone-200 w-[50%] h-full rounded-[20px] text-[20px] flex justify-center items-center "
                    if (activatedAnswersIds.includes(answer.id)) divStyle += "border-1";
                    return (
                        <button className="w-full h-[50px] text-center flex items-center justify-center m-5" key={answer.id} onClick={() => answerClicked(answer.id)}>
                            <div className={divStyle} >{answer.text}</div>
                        </button>
                    )
                })
            }
            <div className="text-end mt-10"><button className="border-1 rounded-lg px-2" onClick={saveClicked}>Mentés</button></div>
        </div> : <><div className="h-full flex justify-center text-red-500">{error}</div><div className="h-full flex justify-center"><button className="border-1 rounded px-2" onClick={() => setError(null)}>Ok</button></div></>
    )
}

export default QuestionDetails;