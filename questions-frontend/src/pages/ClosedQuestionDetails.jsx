import { useEffect } from "react";
import { useParams } from "react-router-dom";
import axios from "../axiosConfig";
import { useState } from "react";

function ClosedQuestionDetails() {

    const { id } = useParams()
    useEffect(() => {
        axios.get(`/api/Visitor/questions/${id}/closedDetails`)
        .then((response) => {
            setError(null);
            setQuestion(response.data.question)
            setAnswers(response.data.answers)
        })
        .catch(error => {
            console.error(error);
            setError("A keresett oldal nem található!")
        })
    }, [id])

    const [error, setError] = useState(null);
    const [question, setQuestion] = useState("");

    const [answers, setAnswers] = useState([{
        text: "",
        count: 0,
        ratio: 0
    }]);


    return (
        !error ?
        <div className="p-5">
            <h1 className="text-center text-[30px] font-bold mb-5">{question}</h1>
            {
                answers.map(answer => {
                    return (
                        <button className="w-full h-[50px] text-center flex items-center justify-center m-5" key={answer.id}>
                            <div className="bg-stone-200 w-[50%] h-full rounded-[20px] text-[20px] flex justify-between items-center px-5" >
                                <div>{answer.text}</div>
                                <div className="flex">
                                    <div className="mr-5">{answer.count} db</div>
                                    <div>{answer.ratio * 100}%</div>
                                </div>
                            </div>
                        </button>
                    )
                })
            }
        </div> : <><div className="h-full flex justify-center text-red-500">{error}</div><div className="h-full flex justify-center"><button className="border-1 rounded px-2" onClick={() => setError(null)}>Ok</button></div></>
    )
}

export default ClosedQuestionDetails;