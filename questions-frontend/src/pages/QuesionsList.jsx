import { useEffect } from "react";
import axios from "../axiosConfig";
import { useState } from "react";
import QuestionItem from "../components/QuestionItem";


function QuestionsList() {

    useEffect(() => {
        axios.get("/api/Visitor/active", {})
        .then(response => {
            console.log(response.data);
            setError(null);
            setQuestionList(response.data.active_questions)
            setFilteredQs(response.data.active_questions)
            setAnsweredList(response.data.answered_by_user)
        })
        .catch(error => {
            console.log(error);
            setError("Hiba a lekérdezés közben. Próbáld újra!");
        })
    }, []);

    const [questionsList, setQuestionList] = useState([]);
    const [answeredList, setAnsweredList] = useState([]);
    const [error, setError] = useState(null);

    const [filteredQs, setFilteredQs] = useState([]);
    const [filteredText, setFilteredText] = useState(null);
    const [filteredStart, setFilteredStart] = useState(null);
    const [filteredEnd, setFilteredEnd] = useState(null);

    function restoreClicked() {
        setFilteredQs(questionsList);
        setFilteredText(null);
        setFilteredStart(null);
        setFilteredEnd(null);
    }

    function filter() {
        let filtered = questionsList;

        if (filteredText) {
            filtered = filtered.filter(q =>
                q.text.toLowerCase().includes(filteredText.toLowerCase())
            );
        }

        if (filteredStart) {
            filtered = filtered.filter(q =>
                new Date(q.startDate) >= new Date(filteredStart)
            );
        }

        if (filteredEnd) {
            filtered = filtered.filter(q =>
                new Date(q.endDate) <= new Date(filteredEnd)
            );
        }

        setFilteredQs(filtered);
    }

    return (
        <div className="p-5">
            <div className="flex mb-10">
                <span className="mr-3">Szűrők:</span>
                <input type="text" className="border-1 rounded-lg mr-3" onChange={e => setFilteredText(e.target.value)}/>
                <div>
                    <span className="mr-3">Kezdés:</span>
                    <input type="datetime-local" className="border-1 rounded-lg mr-3" onChange={e => setFilteredStart(e.target.value)}/>
                </div>
                <div>
                    <span className="mr-3">Lejárat:</span>
                    <input type="datetime-local" className="border-1 rounded-lg mr-3" onChange={e => setFilteredEnd(e.target.value)}/>
                </div>
                <button className="border-1 rounded-lg mr-3 px-1" onClick={filter}>Szűrés</button>
                <button className="border-1 rounded-lg px-1" onClick={restoreClicked}>Visszaállítás</button>
            </div>
            {
                error ? <span>{error}</span> : filteredQs.map((item) => {
                    return <QuestionItem 
                                key={item.id}
                                isClosed = {false}
                                id={item.id}
                                answeredIds={answeredList} 
                                text={item.text} 
                                start={item.startDate} 
                                end={item.endDate}
                            />
                })

            }
        </div>
    )
}

export default QuestionsList;